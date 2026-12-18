using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.PayrollManagement
{
    public class PrlPayrollVariableInputConfiguration : IEntityTypeConfiguration<PrlPayrollVariableInput>
    {
        public void Configure(EntityTypeBuilder<PrlPayrollVariableInput> entity)
        {

            entity.ToTable("PrlPayrollVariableInput", "public");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.InputNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.InputDate).HasColumnType("date");
            entity.Property(x => x.InputType).HasMaxLength(30).HasDefaultValue("Manual").IsRequired();
            entity.Property(x => x.InputStatus).HasMaxLength(30).HasDefaultValue("Draft").IsRequired();
            entity.Property(x => x.CurrencyCode).HasMaxLength(3).HasDefaultValue("IDR").IsRequired();
            entity.Property(x => x.Quantity).HasPrecision(18, 4);
            entity.Property(x => x.Rate).HasPrecision(18, 2);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.SourceType).HasMaxLength(50);
            entity.Property(x => x.AttachmentPath).HasMaxLength(500);
            entity.Property(x => x.SubmittedAt).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.VerifiedAt).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.ApprovedAt).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.RejectedAt).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.DecisionReason).HasMaxLength(500);
            entity.Property(x => x.Notes).HasMaxLength(1000);
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            ConfigureIdentity(entity);

            entity.HasOne(x => x.PayrollRunEmployee).WithMany(x => x.VariableInputs).HasForeignKey(x => x.PayrollRunEmployeeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.PayrollComponent).WithMany().HasForeignKey(x => x.PayrollComponentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.SubmittedByUser).WithMany().HasForeignKey(x => x.SubmittedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.VerifiedByUser).WithMany().HasForeignKey(x => x.VerifiedByUserId).OnDelete(DeleteBehavior.Restrict);
            // Kontrak PGJ-C1 (data-dictionary 2.2): penyetuju/penolak SetNull agar jejak input tetap ada bila akun dihapus.
            entity.HasOne(x => x.ApprovedByUser).WithMany().HasForeignKey(x => x.ApprovedByUserId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(x => x.RejectedByUser).WithMany().HasForeignKey(x => x.RejectedByUserId).OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(x => x.InputNumber).IsUnique().HasFilter("\"IsDelete\" = false");
            entity.HasIndex(x => x.SourceId)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"SourceType\" = 'MdfServiceFee' AND \"SourceId\" IS NOT NULL AND \"InputStatus\" NOT IN ('Cancelled', 'Rejected')")
                .HasDatabaseName("UX_PrlPayrollVariableInput_MedicalFeeClaim");
            // K6 (18 Desember 2026): satu koreksi jasa medis menghasilkan paling banyak SATU input Payroll aktif. Indeks bernama tersendiri
            // (bukan HasIndex(x => x.SourceId) lagi) supaya tidak menimpa indeks klaim di atas yang kolomnya sama.
            entity.HasIndex(new[] { nameof(PrlPayrollVariableInput.SourceId) }, "UX_PrlPayrollVariableInput_MedicalFeeCorrection")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"SourceType\" = 'MdfServiceFeeAdjustment' AND \"SourceId\" IS NOT NULL AND \"InputStatus\" NOT IN ('Cancelled', 'Rejected')");
            entity.HasIndex(x => new { x.PayrollRunEmployeeId, x.PayrollComponentId, x.InputStatus, x.IsDelete });
            entity.HasIndex(x => new { x.SourceType, x.SourceId, x.IsDelete });
        }

        private static void ConfigureIdentity<T>(EntityTypeBuilder<T> entity)
            where T : IdentityModel
        {
            entity.Property(x => x.CreateDateTime)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.IsDelete).HasDefaultValue(false);
            entity.Property(x => x.IsCancel).HasDefaultValue(false);
        }
    }
}
