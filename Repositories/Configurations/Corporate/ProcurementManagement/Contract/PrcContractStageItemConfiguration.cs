using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractStageItem — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractStageItemConfiguration : IEntityTypeConfiguration<PrcContractStageItem>
    {
        public void Configure(EntityTypeBuilder<PrcContractStageItem> builder)
        {
            builder.ToTable("PrcContractStageItem", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContractStageItem_Quantity", "\"Quantity\" > 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Quantity).HasColumnType("numeric(18,3)");

            builder.HasIndex(x => new { x.StageId, x.ContractItemId }).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcContractStageItem_StageId_ContractItemId");

            builder.HasOne(x => x.Stage).WithMany(x => x.Items)
                .HasForeignKey(x => x.StageId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.ContractItem).WithMany()
                .HasForeignKey(x => x.ContractItemId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
