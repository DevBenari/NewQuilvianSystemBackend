using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.FinanceManagement.Payable;

/// <summary>
/// Konfigurasi buku mutasi utang jasa tenaga medis (BE-FIN-148, FIN-DES-145, data-dictionary.md bagian X.1).
/// </summary>
public sealed class FinMedicalServicePayableMovementConfiguration : IEntityTypeConfiguration<FinMedicalServicePayableMovement>
{
    public void Configure(EntityTypeBuilder<FinMedicalServicePayableMovement> entity)
    {
        entity.ToTable("FinMedicalServicePayableMovement", "public", table =>
        {
            table.HasCheckConstraint("CK_FinMedicalServicePayableMovement_Type",
                "\"MovementType\" IN ('PENGAKUAN','PEMBAYARAN-DOKUMEN','PENYESUAIAN')");
            // FIN-VAL-330: nilai mutasi selalu positif dan saldo tidak pernah negatif.
            table.HasCheckConstraint("CK_FinMedicalServicePayableMovement_Amount", "\"Amount\" > 0");
            table.HasCheckConstraint("CK_FinMedicalServicePayableMovement_BalanceNonNegative",
                "\"BalanceBefore\" >= 0 AND \"BalanceAfter\" >= 0");
            // Kamus data X.1: BalanceAfter = BalanceBefore ± Amount sesuai jenis.
            table.HasCheckConstraint("CK_FinMedicalServicePayableMovement_Balance",
                "(\"MovementType\" = 'PENGAKUAN' AND \"BalanceAfter\" = \"BalanceBefore\" + \"Amount\")"
                + " OR (\"MovementType\" = 'PEMBAYARAN-DOKUMEN' AND \"BalanceAfter\" = \"BalanceBefore\" - \"Amount\")"
                + " OR (\"MovementType\" = 'PENYESUAIAN' AND (\"BalanceAfter\" = \"BalanceBefore\" + \"Amount\""
                + " OR \"BalanceAfter\" = \"BalanceBefore\" - \"Amount\"))");
            // Kamus data X.1: PaymentId dan PaymentAllocationId wajib untuk PEMBAYARAN-DOKUMEN.
            table.HasCheckConstraint("CK_FinMedicalServicePayableMovement_PaymentReference",
                "\"MovementType\" <> 'PEMBAYARAN-DOKUMEN' OR (\"PaymentId\" IS NOT NULL AND \"PaymentAllocationId\" IS NOT NULL)");
        });

        entity.HasKey(x => x.Id);

        entity.Property(x => x.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(x => x.Amount).HasPrecision(18, 2);
        entity.Property(x => x.BalanceBefore).HasPrecision(18, 2);
        entity.Property(x => x.BalanceAfter).HasPrecision(18, 2);
        entity.Property(x => x.BusinessDate).HasColumnType("date").IsRequired();
        entity.Property(x => x.OccurredAt).HasColumnType("timestamp with time zone").IsRequired();
        entity.Property(x => x.ReferenceNumber).HasMaxLength(100);
        entity.Property(x => x.Notes).HasMaxLength(500);

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne(x => x.MedicalServicePayable)
            .WithMany()
            .HasForeignKey(x => x.MedicalServicePayableId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_FinMedicalServicePayableMovement_FinMedicalServicePayable_MedicalServicePayableId");

        entity.HasOne<FinPayment>()
            .WithMany()
            .HasForeignKey(x => x.PaymentId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_FinMedicalServicePayableMovement_FinPayment_PaymentId");

        entity.HasOne<FinPaymentAllocation>()
            .WithMany()
            .HasForeignKey(x => x.PaymentAllocationId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_FinMedicalServicePayableMovement_FinPaymentAllocation_PaymentAllocationId");

        entity.HasIndex(x => new { x.MedicalServicePayableId, x.OccurredAt })
            .HasDatabaseName("IX_FinMedicalServicePayableMovement_MedicalServicePayableId_OccurredAt");
        entity.HasIndex(x => x.BusinessDate).HasDatabaseName("IX_FinMedicalServicePayableMovement_BusinessDate");
        entity.HasIndex(x => x.PaymentId).HasDatabaseName("IX_FinMedicalServicePayableMovement_PaymentId");
        entity.HasIndex(x => x.PaymentAllocationId).HasDatabaseName("IX_FinMedicalServicePayableMovement_PaymentAllocationId");
        entity.HasIndex(x => x.CorrelationId).HasDatabaseName("IX_FinMedicalServicePayableMovement_CorrelationId");
    }
}
