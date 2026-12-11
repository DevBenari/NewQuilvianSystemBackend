using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractAddendumItem — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractAddendumItemConfiguration : IEntityTypeConfiguration<PrcContractAddendumItem>
    {
        public void Configure(EntityTypeBuilder<PrcContractAddendumItem> builder)
        {
            builder.ToTable("PrcContractAddendumItem", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContractAddendumItem_NewQuantity", "\"NewQuantity\" >= 0");
                table.HasCheckConstraint("CK_PrcContractAddendumItem_NewUnitPrice", "\"NewUnitPrice\" > 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.NewQuantity).HasColumnType("numeric(18,3)");
            builder.Property(x => x.NewUnitPrice).HasColumnType("numeric(18,2)");

            builder.HasIndex(x => new { x.AddendumId, x.ContractItemId }).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcContractAddendumItem_AddendumId_ContractItemId");

            builder.HasOne(x => x.Addendum).WithMany(x => x.Items)
                .HasForeignKey(x => x.AddendumId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.ContractItem).WithMany()
                .HasForeignKey(x => x.ContractItemId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
