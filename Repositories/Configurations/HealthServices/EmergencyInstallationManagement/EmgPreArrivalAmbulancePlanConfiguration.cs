using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.EmergencyInstallationManagement
{
    public class EmgPreArrivalAmbulancePlanConfiguration : IEntityTypeConfiguration<EmgPreArrivalAmbulancePlan>
    {
        public void Configure(EntityTypeBuilder<EmgPreArrivalAmbulancePlan> builder)
        {
            builder.ToTable("EmgPreArrivalAmbulancePlan", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ServiceDirection).HasMaxLength(10).IsRequired();
            builder.Property(x => x.DistanceCategory).HasMaxLength(30).IsRequired();
            builder.Property(x => x.OriginLocation).HasMaxLength(250).IsRequired();
            builder.Property(x => x.DestinationLocation).HasMaxLength(250).IsRequired();
            builder.Property(x => x.DistanceKm).HasPrecision(9, 2);
            builder.Property(x => x.Notes).HasMaxLength(500);
            builder.Property(x => x.BillingMethod).HasMaxLength(30).IsRequired();
            builder.Property(x => x.IntegrationStatus).HasMaxLength(40).IsRequired();
            builder.Property(x => x.IntegrationMessage).HasMaxLength(500);
            builder.Property(x => x.LastAttemptAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.PostedAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            builder.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
            builder.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
            builder.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
            builder.Property(x => x.IsDelete).HasDefaultValue(false);
            builder.Property(x => x.IsCancel).HasDefaultValue(false);

            // Satu rencana per reservasi; satu kunci idempotensi per rencana; satu perjalanan Billing ditunjuk paling banyak
            // satu rencana (mencegah dua reservasi mengklaim perjalanan yang sama).
            builder.HasIndex(x => x.ReservationId).IsUnique();
            builder.HasIndex(x => x.IdempotencyKey).IsUnique();
            builder.HasIndex(x => x.AmbulanceTripId).IsUnique().HasFilter("\"AmbulanceTripId\" IS NOT NULL");
            builder.HasIndex(x => new { x.IntegrationStatus, x.EncounterId });

            builder.HasOne(x => x.Reservation).WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<MstTariff>().WithMany().HasForeignKey(x => x.TariffId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
