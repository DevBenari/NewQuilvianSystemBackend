using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractStage — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractStageConfiguration : IEntityTypeConfiguration<PrcContractStage>
    {
        public void Configure(EntityTypeBuilder<PrcContractStage> builder)
        {
            builder.ToTable("PrcContractStage", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContractStage_StageNo", "\"StageNo\" >= 1");
                table.HasCheckConstraint("CK_PrcContractStage_ProgressPercent", "\"ProgressPercent\" IS NULL OR (\"ProgressPercent\" >= 0 AND \"ProgressPercent\" <= 100)");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.StageValue).HasColumnType("numeric(18,2)");
            builder.Property(x => x.ProgressPercent).HasColumnType("numeric(5,2)");

            builder.HasIndex(x => new { x.ContractId, x.StageNo }).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcContractStage_ContractId_StageNo");

            builder.HasOne(x => x.Contract).WithMany(x => x.Stages)
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
