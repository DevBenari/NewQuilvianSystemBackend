using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Configurations;

public sealed class BilAmbulanceTripConfiguration : IEntityTypeConfiguration<BilAmbulanceTrip>
{
    public void Configure(EntityTypeBuilder<BilAmbulanceTrip> entity)
    {
        entity.ToTable("BilAmbulanceTrip", "public");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.TariffCodeSnapshot).HasMaxLength(50).IsRequired();
        entity.Property(x => x.TariffNameSnapshot).HasMaxLength(250).IsRequired();
        entity.Property(x => x.UnitPriceSnapshot).HasPrecision(18, 2);
        entity.Property(x => x.ServiceDirection).HasMaxLength(10).IsRequired();
        entity.Property(x => x.DistanceCategory).HasMaxLength(30).IsRequired();
        entity.Property(x => x.OriginLocation).HasMaxLength(250).IsRequired();
        entity.Property(x => x.DestinationLocation).HasMaxLength(250).IsRequired();
        entity.Property(x => x.DistanceKm).HasPrecision(9, 2);
        entity.Property(x => x.Notes).HasMaxLength(500);
        entity.Property(x => x.RegionVerificationStatus).HasMaxLength(30).IsRequired();
        entity.Property(x => x.PayloadHash).HasMaxLength(64).IsRequired();
        entity.Property(x => x.RegularUnitPriceSnapshot).HasPrecision(18, 2);
        entity.Property(x => x.PricingSource).HasMaxLength(30);
        entity.Property(x => x.PriceBasis).HasMaxLength(40);
        entity.Property(x => x.InsuranceTariffCodeSnapshot).HasMaxLength(50);
        entity.Property(x => x.PayerKind).HasMaxLength(30);
        entity.Property(x => x.InsuranceProviderNameSnapshot).HasMaxLength(250);
        entity.Property(x => x.BenefitPlanCodeSnapshot).HasMaxLength(100);
        entity.Property(x => x.ServiceDate).HasColumnType("date");
        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        // Satu perjalanan = satu item invoice = satu Idempotency-Key. Submit ulang tidak melahirkan baris kedua.
        entity.HasIndex(x => x.IdempotencyKey).IsUnique();
        entity.HasIndex(x => x.InvoiceItemId).IsUnique();
        entity.HasIndex(x => new { x.EncounterId, x.CreateDateTime });
        entity.HasIndex(x => x.InvoiceId);

        // Pencarian "versi kontrak ini sudah dipakai perjalanan mana" (penjaga perubahan material MstInsuranceTariff).
        entity.HasIndex(x => x.InsuranceTariffId).HasFilter("\"InsuranceTariffId\" IS NOT NULL");
        entity.HasOne<MstInsuranceTariff>().WithMany().HasForeignKey(x => x.InsuranceTariffId).OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.Invoice).WithMany().HasForeignKey(x => x.InvoiceId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(x => x.InvoiceItem).WithMany().HasForeignKey(x => x.InvoiceItemId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<MstTariff>().WithMany().HasForeignKey(x => x.TariffId).OnDelete(DeleteBehavior.Restrict);
    }
}
