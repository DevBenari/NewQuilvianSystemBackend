using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.FinanceManagement.Tax;

/// <summary>
/// Konfigurasi register setoran pajak (BE-FIN-157). Kontrak: data-dictionary.md bagian Y.1
/// (blueprint Finance Revisi 25, approved 9 Desember 2026). Migration AddFinTaxDeposit milik
/// BE-FIN-158 dan dibuat pemilik.
/// </summary>
public sealed class FinTaxDepositConfiguration : IEntityTypeConfiguration<FinTaxDeposit>
{
    public void Configure(EntityTypeBuilder<FinTaxDeposit> entity)
    {
        entity.ToTable("FinTaxDeposit", "public", table =>
        {
            // FIN-VAL-331 — harus sama dengan FinTaxDepositTypes.Ordered.
            table.HasCheckConstraint("CK_FinTaxDeposit_DepositTaxType",
                "\"DepositTaxType\" IN ('PPH21','PPH23','PPH4_2','PPH26','PPH25','PPH29','PPN','OTHER')");
            // FIN-VAL-332
            table.HasCheckConstraint("CK_FinTaxDeposit_TaxPeriodYear",
                "\"TaxPeriodYear\" BETWEEN 2000 AND 2100");
            table.HasCheckConstraint("CK_FinTaxDeposit_TaxPeriodMonth",
                "\"TaxPeriodMonth\" BETWEEN 1 AND 12");
            // FIN-VAL-336 (lapis DB; "tanpa sen" dijaga service)
            table.HasCheckConstraint("CK_FinTaxDeposit_Amount", "\"Amount\" > 0");
            // FIN-VAL-344
            table.HasCheckConstraint("CK_FinTaxDeposit_CancelReason",
                "\"IsCancel\" = false OR \"CancelReason\" IS NOT NULL");
        });

        entity.HasKey(x => x.Id);

        entity.Property(x => x.DepositNumber).HasMaxLength(30).IsRequired();
        entity.Property(x => x.DepositTaxType).HasMaxLength(10).IsRequired();
        entity.Property(x => x.TaxPeriodYear).HasColumnType("integer");
        entity.Property(x => x.TaxPeriodMonth).HasColumnType("smallint");
        entity.Property(x => x.DepositDate).HasColumnType("date");
        entity.Property(x => x.Ntpn).HasMaxLength(50).IsRequired();
        entity.Property(x => x.Amount).HasPrecision(18, 2);
        entity.Property(x => x.Notes).HasMaxLength(500);
        entity.Property(x => x.CancelReason).HasMaxLength(500);
        entity.Property(x => x.RowVersion).IsConcurrencyToken().IsRequired();

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        // Ringkasan masa, sumber setoran Accounting, daftar per masa (FIN-DES-156, FIN-DES-157).
        entity.HasIndex(x => new { x.LegalEntityId, x.TaxPeriodYear, x.TaxPeriodMonth, x.DepositTaxType })
            .HasDatabaseName("IX_FinTaxDeposit_Period");

        // Anti-ganda NTPN di antara setoran aktif (FIN-DES-154, FIN-VAL-339). NTPN yang sama tetap
        // boleh pada jenis atau masa lain (FIN-OQ-157).
        entity.HasIndex(x => new { x.LegalEntityId, x.DepositTaxType, x.TaxPeriodYear, x.TaxPeriodMonth, x.Ntpn })
            .IsUnique()
            .HasFilter("\"IsCancel\" = false AND \"IsDelete\" = false")
            .HasDatabaseName("UX_FinTaxDeposit_ActiveNtpn");

        // Nomor setoran unik tanpa filter: setoran tidak pernah dihapus (FIN-DES-153, QBE-CODE-004).
        entity.HasIndex(x => x.DepositNumber)
            .IsUnique()
            .HasDatabaseName("UX_FinTaxDeposit_Number");

        // Baris setoran PPh 25/29 dan Pajak Lainnya per bulan pembukuan (FIN-DES-158).
        entity.HasIndex(x => x.DepositDate)
            .HasDatabaseName("IX_FinTaxDeposit_DepositDate");

        // Index FK yang akan dibuat konvensi EF; dinamai eksplisit supaya terlihat di review
        // migration (delta teknis atas kamus data Y.1 — lihat laporan BE-FIN-157).
        entity.HasIndex(x => x.SourceBankAccountId)
            .HasDatabaseName("IX_FinTaxDeposit_SourceBankAccountId");

        // MstLegalEntity dan MstBankAccount dirujuk saja dan tidak disalin — WithMany() tanpa
        // navigasi balik, Restrict supaya master tidak terhapus selama dirujuk setoran.
        entity.HasOne(x => x.LegalEntity)
            .WithMany()
            .HasForeignKey(x => x.LegalEntityId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.SourceBankAccount)
            .WithMany()
            .HasForeignKey(x => x.SourceBankAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
