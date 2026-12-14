using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContract — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractConfiguration : IEntityTypeConfiguration<PrcContract>
    {
        public void Configure(EntityTypeBuilder<PrcContract> builder)
        {
            builder.ToTable("PrcContract", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContract_ContractType", "\"ContractType\" IN ('SPK', 'CONTRACT')");
                table.HasCheckConstraint("CK_PrcContract_Dates", "\"StartDate\" <= \"EndDate\"");
                table.HasCheckConstraint("CK_PrcContract_Status", "\"Status\" IN ('DRAFT', 'PENDING_APPROVAL', 'RETURNED', 'ACTIVE', 'COMPLETION_PENDING_APPROVAL', 'TERMINATION_PENDING_APPROVAL', 'COMPLETED', 'TERMINATED', 'REJECTED')");
                table.HasCheckConstraint("CK_PrcContract_TerminationReason", "\"Status\" NOT IN ('TERMINATION_PENDING_APPROVAL', 'TERMINATED') OR length(btrim(coalesce(\"TerminationReason\", ''))) > 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ContractNumber).HasMaxLength(20);
            builder.Property(x => x.ContractType).HasMaxLength(20).IsRequired();
            builder.Property(x => x.PurchaseOrderNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ProcurementTypeCode).HasMaxLength(30).IsRequired();
            builder.Property(x => x.DocumentNumber).HasMaxLength(100);
            builder.Property(x => x.OriginalValue).HasColumnType("numeric(18,2)");
            builder.Property(x => x.CurrentValue).HasColumnType("numeric(18,2)");
            builder.Property(x => x.HospitalSignatoryName).HasMaxLength(150);
            builder.Property(x => x.HospitalSignatoryPosition).HasMaxLength(150);
            builder.Property(x => x.VendorSignatoryName).HasMaxLength(150);
            builder.Property(x => x.VendorSignatoryPosition).HasMaxLength(150);
            builder.Property(x => x.TermsSummary).HasMaxLength(2000);
            builder.Property(x => x.Status).HasMaxLength(40).IsRequired();
            builder.Property(x => x.CompletionReason).HasMaxLength(500);
            builder.Property(x => x.TerminationReason).HasMaxLength(500);
            builder.Property(x => x.RowVersion).IsConcurrencyToken();

            builder.HasIndex(x => x.PackageId).IsUnique().HasFilter("\"Status\" <> 'REJECTED' AND \"IsDelete\" = false").HasDatabaseName("IX_PrcContract_LivePerPackage");
            builder.HasIndex(x => x.ContractNumber).IsUnique().HasFilter("\"ContractNumber\" IS NOT NULL AND \"IsDelete\" = false").HasDatabaseName("IX_PrcContract_ContractNumber");
            builder.HasIndex(x => x.FiscalYear);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.WorkflowInstanceId);
            builder.HasIndex(x => x.RecordedByUserId);

            builder.HasOne(x => x.ContractTypeRule).WithMany()
                .HasForeignKey(x => x.ContractTypeRuleId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Package).WithMany()
                .HasForeignKey(x => x.PackageId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Award).WithMany()
                .HasForeignKey(x => x.AwardId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Supplier).WithMany()
                .HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
