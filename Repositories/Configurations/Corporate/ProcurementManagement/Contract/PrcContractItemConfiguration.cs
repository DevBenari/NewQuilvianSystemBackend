using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractItem — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractItemConfiguration : IEntityTypeConfiguration<PrcContractItem>
    {
        public void Configure(EntityTypeBuilder<PrcContractItem> builder)
        {
            builder.ToTable("PrcContractItem", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContractItem_OriginalQuantity", "\"OriginalQuantity\" > 0");
                table.HasCheckConstraint("CK_PrcContractItem_CurrentQuantity", "\"CurrentQuantity\" >= 0");
                table.HasCheckConstraint("CK_PrcContractItem_UnitPrice", "\"UnitPrice\" > 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Specification).HasMaxLength(2000);
            builder.Property(x => x.OriginalQuantity).HasColumnType("numeric(18,3)");
            builder.Property(x => x.CurrentQuantity).HasColumnType("numeric(18,3)");
            builder.Property(x => x.UnitPrice).HasColumnType("numeric(18,2)");
            builder.Property(x => x.CurrentAmount).HasColumnType("numeric(18,2)");

            builder.HasIndex(x => new { x.ContractId, x.PackageItemId }).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcContractItem_ContractId_PackageItemId");

            builder.HasOne(x => x.Contract).WithMany(x => x.Items)
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.PackageItem).WithMany()
                .HasForeignKey(x => x.PackageItemId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Item).WithMany()
                .HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
