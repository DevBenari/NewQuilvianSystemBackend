using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractTerm — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractTermConfiguration : IEntityTypeConfiguration<PrcContractTerm>
    {
        public void Configure(EntityTypeBuilder<PrcContractTerm> builder)
        {
            builder.ToTable("PrcContractTerm", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContractTerm_TermNo", "\"TermNo\" >= 1");
                table.HasCheckConstraint("CK_PrcContractTerm_Amount", "\"Amount\" > 0");
                table.HasCheckConstraint("CK_PrcContractTerm_Condition", "\"ConditionType\" = 'DATE' OR (\"ConditionType\" = 'BAST_COUNT' AND \"ConditionBastCount\" IS NOT NULL AND \"ConditionBastCount\" >= 1)");
                table.HasCheckConstraint("CK_PrcContractTerm_Status", "\"Status\" IN ('PLANNED', 'CONDITION_MET', 'NOT_APPLICABLE')");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Amount).HasColumnType("numeric(18,2)");
            builder.Property(x => x.ConditionType).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Status).HasMaxLength(20).IsRequired();

            builder.HasIndex(x => new { x.ContractId, x.TermNo }).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcContractTerm_ContractId_TermNo");

            builder.HasOne(x => x.Contract).WithMany(x => x.Terms)
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
