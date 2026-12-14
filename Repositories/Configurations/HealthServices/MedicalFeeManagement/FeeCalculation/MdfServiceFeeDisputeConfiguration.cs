using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.MedicalFeeManagement.FeeCalculation
{
    /// <summary>
    /// Konfigurasi EF Core sanggahan dokter atas draf hasil jasa (MdfServiceFeeDispute).
    /// </summary>
    public class MdfServiceFeeDisputeConfiguration : IEntityTypeConfiguration<MdfServiceFeeDispute>
    {
        public void Configure(EntityTypeBuilder<MdfServiceFeeDispute> builder)
        {
            builder.ToTable("MdfServiceFeeDispute", "public", table =>
            {
                table.HasCheckConstraint("CK_MdfServiceFeeDispute_Status", "\"Status\" IN ('Open','Rejected','Corrected')");
                table.HasCheckConstraint("CK_MdfServiceFeeDispute_PayeeType", "\"PayeeType\" IN ('Doctor','Workforce')");
                table.HasCheckConstraint("CK_MdfServiceFeeDispute_Resolved",
                    "(\"Status\" = 'Open' AND \"ResolvedBy\" IS NULL AND \"ResolvedAt\" IS NULL) OR (\"Status\" <> 'Open' AND \"ResolvedBy\" IS NOT NULL AND \"ResolvedAt\" IS NOT NULL AND \"ResolutionNote\" IS NOT NULL)");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ReviewId).IsRequired();
            builder.Property(x => x.PeriodId).IsRequired();
            builder.Property(x => x.PayeeType).HasMaxLength(30).IsRequired();
            builder.Property(x => x.PayeeReferenceId).IsRequired();
            builder.Property(x => x.VersionNo).IsRequired();
            builder.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.Status).HasMaxLength(30).IsRequired().HasDefaultValue(MdfDisputeStatuses.Open);
            builder.Property(x => x.RaisedBy).IsRequired();
            builder.Property(x => x.RaisedAt).IsRequired();
            builder.Property(x => x.ResolutionNote).HasMaxLength(1000);
            builder.Property(x => x.RowVersion).IsConcurrencyToken();

            // Gerbang pengesahan: cari sanggahan terbuka per periode.
            builder.HasIndex(x => new { x.PeriodId, x.Status })
                .HasDatabaseName("IX_MdfServiceFeeDispute_Period_Status");

            // Hanya satu sanggahan terbuka per review.
            builder.HasIndex(x => x.ReviewId)
                .IsUnique()
                .HasDatabaseName("UX_MdfServiceFeeDispute_Review_Open")
                .HasFilter("\"Status\" = 'Open' AND \"IsDelete\" = false");

            builder.HasOne(x => x.Review)
                .WithMany(x => x.Disputes)
                .HasForeignKey(x => x.ReviewId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
