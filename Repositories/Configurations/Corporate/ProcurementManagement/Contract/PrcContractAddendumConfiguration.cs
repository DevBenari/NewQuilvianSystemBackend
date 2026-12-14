using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractAddendum — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractAddendumConfiguration : IEntityTypeConfiguration<PrcContractAddendum>
    {
        public void Configure(EntityTypeBuilder<PrcContractAddendum> builder)
        {
            builder.ToTable("PrcContractAddendum", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContractAddendum_Changes", "\"ChangesValue\" OR \"ChangesTime\" OR \"ChangesScope\"");
                table.HasCheckConstraint("CK_PrcContractAddendum_Reason", "length(btrim(coalesce(\"Reason\", ''))) > 0");
                table.HasCheckConstraint("CK_PrcContractAddendum_Status", "\"Status\" IN ('DRAFT', 'PENDING_APPROVAL', 'RETURNED', 'APPROVED', 'REJECTED')");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AddendumNumber).HasMaxLength(20);
            builder.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.ProposedValue).HasColumnType("numeric(18,2)");
            builder.Property(x => x.ProposedStagesJson).HasColumnType("jsonb").IsRequired();
            builder.Property(x => x.ProposedTermsJson).HasColumnType("jsonb").IsRequired();
            builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
            builder.Property(x => x.RowVersion).IsConcurrencyToken();

            builder.HasIndex(x => x.ContractId).IsUnique().HasFilter("\"Status\" IN ('DRAFT', 'PENDING_APPROVAL', 'RETURNED') AND \"IsDelete\" = false").HasDatabaseName("IX_PrcContractAddendum_OpenPerContract");
            builder.HasIndex(x => x.AddendumNumber).IsUnique().HasFilter("\"AddendumNumber\" IS NOT NULL AND \"IsDelete\" = false").HasDatabaseName("IX_PrcContractAddendum_AddendumNumber");
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.WorkflowInstanceId);

            builder.HasOne(x => x.Contract).WithMany()
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
